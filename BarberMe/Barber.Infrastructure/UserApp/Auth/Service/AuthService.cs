using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Barber.Application.UserApp.Auth.Commands;
using Barber.Application.UserApp.Auth.Models.RequestModels;
using Barber.Application.UserApp.Auth.Services;
using Barber.Domain.Common.Commands;
using Barber.Domain.Users;
using Barber.Infrastructure.Exceptions;
using Barber.Persistence.DataContext;
using Barber.Persistence.Extensions;
using Barber.Persistence.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Barber.Infrastructure.UserApp.Auth.Service;

public class AuthService : IAuthService
{
    private readonly IUserRepository userRepository;
    private readonly IConfiguration configuration;
    private readonly IConfigurationSection config;
    private readonly AppDbContext dbContext;
    private readonly IMapper mapper;

    public AuthService(
        IUserRepository userRepository,
        IConfiguration configuration,
        AppDbContext dbContext,
        IMapper mapper)
    {
        this.userRepository = userRepository;
        this.configuration = configuration;
        this.config = configuration.GetSection("Email");
        this.dbContext = dbContext;
        this.mapper = mapper;
    }

    public async ValueTask<ResponseAuth> LoginAsync(Login user, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
    {
        var existingUser = await userRepository.Get(u => u.UserName == user.Username)
            .FirstOrDefaultAsync(cancellationToken: cancellationToken);

        if (existingUser is null)
            throw new NotFoundException("Login or Password is incorrect");

        if (!PasswordHelper.VerifyPassword(existingUser.PasswordHash, user.Password))
        {
            throw new NotFoundException("Login or Password is incorrect");
        }

        // var userProfile = existingUser.UserProfile;
        var result = await GenerateToken(existingUser, commandOptions, cancellationToken);
        var userProfile = existingUser.UserProfile;
        return new ResponseAuth
        {
            Token = result,
            HasProfile = userProfile != null,
        };
    }

    public async ValueTask<ResponseAuth> LoginByGoogleAsync(
        LoginByGoogleCommand user,
        CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
    {
        var existingUser = await userRepository.Get(u => u.Email == user.Email)
            .Include(u => u.UserDevices)
            .FirstOrDefaultAsync(cancellationToken: cancellationToken);

        if (existingUser != null)
        {
            var device = await dbContext.UserDevicees.Where(u => u.DeviceId == user.DeviceId)
                .FirstOrDefaultAsync(cancellationToken: cancellationToken);

            if (device is not null)
            {
                if (device.ClintId != existingUser.Id)
                {
                    var findUser = await dbContext.Clints.Where(u => u.Id == device.ClintId)
                        .FirstOrDefaultAsync(cancellationToken: cancellationToken);
                    dbContext.Clints.Remove(findUser);
                    var newDevice = new UserDevice
                    {
                        Id = Guid.NewGuid(),
                        ClintId = existingUser.Id,
                        DeviceId = device.DeviceId,
                        DeviceToken = device.DeviceToken,
                        Role = UserRole.User
                    };
                    dbContext.UserDevicees.Add(newDevice);
                    await dbContext.SaveChangesAsync(cancellationToken);
                }
            }


            await userRepository.UpdateAsync(existingUser, commandOptions, cancellationToken);

            // var userProfile = existingUser.UserProfile;
            var token = await GenerateToken(existingUser, commandOptions, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            var userProfile = existingUser.UserProfile;


            return new ResponseAuth
            {
                Token = token,
                HasProfile = userProfile != null,
            };
        }

        var findUserByDevice = await dbContext.UserDevicees
            .Where(u => u.DeviceId == user.DeviceId)
            .Include(u => u.Clint)
            .FirstOrDefaultAsync(cancellationToken: cancellationToken);

        if (findUserByDevice != null)
        {
            findUserByDevice.Clint.UserName = user.GoogleDisplayName;
            findUserByDevice.Clint.GoogleDisplayName = user.GoogleDisplayName;
            findUserByDevice.Clint.GoogleId = user.GoogleId;
            findUserByDevice.Clint.GooglePhotoUrl = user.GooglePhotoUrl;
            findUserByDevice.Clint.PhoneNumber = user.PhoneNumber;
            findUserByDevice.Clint.Email = user.Email;
            findUserByDevice.Clint.Role = UserRole.User;
            findUserByDevice.Role = UserRole.User;

            dbContext.UserDevicees.Update(findUserByDevice);

            await userRepository.UpdateAsync(findUserByDevice.Clint, commandOptions, cancellationToken);

            var token = await GenerateToken(findUserByDevice.Clint, commandOptions, cancellationToken);

            return new ResponseAuth
            {
                Token = token,
            };
        }

        return new ResponseAuth
        {
            Token = "",
        };
    }


    public async ValueTask<string> LoginByTelegramAsync(Clint user, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
        => await GenerateToken(user, commandOptions, cancellationToken);

    private async ValueTask<string> GenerateToken(Clint user,
        CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
    {
        var authSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration["JWT:Secret"] ?? string.Empty));

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.MobilePhone, user.PhoneNumber ?? string.Empty)
        };

        var token = new JwtSecurityToken(
            audience: configuration["JWT:Audience"],
            issuer: configuration["JWT:Issuer"],
            expires: DateTime.Now.AddDays(int.Parse(configuration["JWT:ExpireDate"] ?? "30")),
            claims: claims,
            signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }


    public async ValueTask<bool> LogOutAsync(string deviceId, CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
    {
        var findDevice = await dbContext.UserDevicees
            .Where(u => u.DeviceId == deviceId)
            .FirstOrDefaultAsync(cancellationToken: cancellationToken);


        if (findDevice != null)
        {
            var newGuestUser = new Clint()
            {
                Id = Guid.NewGuid(),
                UserName = $"Guest-{Guid.NewGuid()}",
                Email = $"Guest-{Guid.NewGuid()}@gmail.com",
                PasswordHash = PasswordHelper.HashPassword(deviceId),
                Role = UserRole.Guest
            };

            findDevice.ClintId = newGuestUser.Id;
            findDevice.Role = UserRole.Guest;
            dbContext.UserDevicees.Update(findDevice);
            await dbContext.Clints.AddAsync(newGuestUser, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }

        return false;
    }

    public async ValueTask<string> LoginAsGuest(string deviceId, string deviceToken,
        CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
    {
        var findDevice = await dbContext.UserDevicees
            .Include(d => d.Clint)
            .FirstOrDefaultAsync(d => d.DeviceId == deviceId, cancellationToken);

        if (findDevice != null)
        {
            if (findDevice.Clint.Role == UserRole.Guest)
            {
                dbContext.Clints.Remove(findDevice.Clint);
                await dbContext.SaveChangesAsync(cancellationToken);
            }
            else
            {
                dbContext.UserDevicees.Remove(findDevice);
            }
        }

        var user = new Clint()
        {
            Id = Guid.NewGuid(),
            UserName = $"Guest-{Guid.NewGuid()}",
            Email = $"Guest-{Guid.NewGuid()}@gmail.com",
            PasswordHash = PasswordHelper.HashPassword(deviceId),
            Role = UserRole.Guest
        };
        dbContext.Clints.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);
        var newDevice = new UserDevice
        {
            Id = Guid.NewGuid(),
            DeviceId = deviceId,
            DeviceToken = deviceToken,
            ClintId = user.Id,
            Role = UserRole.Guest
        };

        dbContext.UserDevicees.Add(newDevice);
        await dbContext.SaveChangesAsync(cancellationToken);

        return await GenerateToken(user, commandOptions, cancellationToken);
    }

    public async ValueTask<bool> UpdateDeviceToken(string deviceId, string deviceToken,
        CommandOptions commandOptions = default,
        CancellationToken cancellationToken = default)
    {
        var findDevice = await dbContext.UserDevicees
            .Include(d => d.Clint)
            .FirstOrDefaultAsync(d => d.DeviceId == deviceId, cancellationToken);

        if (findDevice != null)
        {
            findDevice.DeviceToken = deviceToken;
            dbContext.UserDevicees.Update(findDevice);
            await dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }

        return false;
    }


    private async Task<string> GetTaneeshLogoBase64()
    {
        try
        {
            // Local logo faylini tekshirish
            var logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "taneesh-logo.svg");

            if (File.Exists(logoPath))
            {
                var logoBytes = await File.ReadAllBytesAsync(logoPath);
                return Convert.ToBase64String(logoBytes);
            }
            else
            {
                // Online'dan yuklash va saqlash
                using var httpClient = new HttpClient();
                var logoBytes = await httpClient.GetByteArrayAsync("https://taneesh.uz/icons/taneesh.svg");

                // Papkani yaratish va faylni saqlash
                Directory.CreateDirectory(Path.GetDirectoryName(logoPath));
                await File.WriteAllBytesAsync(logoPath, logoBytes);

                return Convert.ToBase64String(logoBytes);
            }
        }
        catch
        {
            // Agar hech narsa ishlamasa, oddiy matn qaytarish
            return ""; // Yoki default SVG Base64
        }
    }

    private async Task<string> CreateEmailTemplate(string email, int verificationCode)
    {
        var logoBase64 = await GetTaneeshLogoBase64();
        var logoSrc = string.IsNullOrEmpty(logoBase64)
            ? "https://taneesh.uz/icons/taneesh.svg" // Fallback
            : $"data:image/svg+xml;base64,{logoBase64}"; // Base64

        return $@"
        <!DOCTYPE html>
        <html lang=""uz"">
        <head>
            <meta charset=""UTF-8"">
            <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
            <title>Taneesh - Tasdiqlash kodi</title>
            <style>
                * {{
                    margin: 0;
                    padding: 0;
                    box-sizing: border-box;
                }}
        
                body {{
                    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                    min-height: 100vh;
                    padding: 20px;
                }}
        
                .container {{
                    max-width: 600px;
                    margin: 0 auto;
                    background: #ffffff;
                    border-radius: 20px;
                    box-shadow: 0 20px 40px rgba(0, 0, 0, 0.1);
                    overflow: hidden;
                }}
        
                .header {{
                    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                    padding: 40px 20px;
                    text-align: center;
                    color: white;
                }}
        
                .logo {{
                    width: 80px;
                    height: 80px;
                    margin: 0 auto 20px;
                    background: white;
                    border-radius: 50%;
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    box-shadow: 0 10px 30px rgba(0, 0, 0, 0.2);
                }}
        
                .logo img {{
                    width: 50px;
                    height: 50px;
                }}
        
                .header h1 {{
                    font-size: 28px;
                    font-weight: 700;
                    margin-bottom: 10px;
                    text-shadow: 0 2px 4px rgba(0, 0, 0, 0.3);
                }}
        
                .header p {{
                    font-size: 16px;
                    opacity: 0.9;
                }}
        
                .content {{
                    padding: 40px 30px;
                    text-align: center;
                }}
        
                .welcome-text {{
                    font-size: 18px;
                    color: #2c3e50;
                    margin-bottom: 30px;
                    line-height: 1.6;
                }}
        
                .code-container {{
                    background: linear-gradient(135deg, #f8f9fa 0%, #e9ecef 100%);
                    border-radius: 15px;
                    padding: 30px;
                    margin: 30px 0;
                    position: relative;
                    border: 2px dashed #667eea;
                }}
        
                .code-label {{
                    font-size: 14px;
                    color: #6c757d;
                    margin-bottom: 15px;
                    text-transform: uppercase;
                    letter-spacing: 1px;
                }}
        
                .verification-code {{
                    font-size: 32px;
                    font-weight: 700;
                    color: #667eea;
                    font-family: 'Courier New', monospace;
                    letter-spacing: 8px;
                    margin: 20px 0;
                    cursor: pointer;
                    padding: 15px;
                    background: white;
                    border-radius: 10px;
                    box-shadow: 0 5px 15px rgba(0, 0, 0, 0.1);
                    transition: all 0.3s ease;
                    user-select: all;
                }}
        
                .verification-code:hover {{
                    transform: translateY(-2px);
                    box-shadow: 0 10px 25px rgba(0, 0, 0, 0.15);
                    background: #f8f9fa;
                }}
        
                .copy-instruction {{
                    font-size: 12px;
                    color: #6c757d;
                    margin-top: 10px;
                }}
        
                .instructions {{
                    background: #e3f2fd;
                    border-radius: 10px;
                    padding: 20px;
                    margin: 30px 0;
                    border-left: 4px solid #2196f3;
                }}
        
                .instructions h3 {{
                    color: #1976d2;
                    margin-bottom: 15px;
                    font-size: 16px;
                }}
        
                .instructions ol {{
                    text-align: left;
                    color: #424242;
                    padding-left: 20px;
                }}
        
                .instructions li {{
                    margin: 8px 0;
                    font-size: 14px;
                }}
        
                .app-info {{
                    background: linear-gradient(135deg, #fff3e0 0%, #ffecb3 100%);
                    border-radius: 10px;
                    padding: 20px;
                    margin: 30px 0;
                    border-left: 4px solid #ff9800;
                }}
        
                .app-info h3 {{
                    color: #ef6c00;
                    margin-bottom: 10px;
                    font-size: 16px;
                }}
        
                .app-info p {{
                    color: #424242;
                    font-size: 14px;
                    line-height: 1.5;
                }}
        
                .footer {{
                    background: #f8f9fa;
                    padding: 30px;
                    text-align: center;
                    border-top: 1px solid #e9ecef;
                }}
        
                .footer p {{
                    color: #6c757d;
                    font-size: 14px;
                    margin: 5px 0;
                }}
        
                .social-links {{
                    margin: 20px 0;
                }}
        
                .timestamp {{
                    font-size: 12px;
                    color: #adb5bd;
                    margin-top: 20px;
                }}
        
                @media (max-width: 600px) {{
                    body {{
                        padding: 10px;
                    }}
            
                    .container {{
                        border-radius: 15px;
                    }}
            
                    .header {{
                        padding: 30px 15px;
                    }}
            
                    .header h1 {{
                        font-size: 24px;
                    }}
            
                    .content {{
                        padding: 30px 20px;
                    }}
            
                    .verification-code {{
                        font-size: 28px;
                        letter-spacing: 6px;
                    }}
            
                    .welcome-text {{
                        font-size: 16px;
                    }}
                }}
        
                @media (max-width: 400px) {{
                    .verification-code {{
                        font-size: 24px;
                        letter-spacing: 4px;
                    }}
            
                    .header h1 {{
                        font-size: 22px;
                    }}
                }}
            </style>
        </head>
        <body>
            <div class=""container"">
                <div class=""header"">
                    <div class=""logo"">
                        <img src=""{logoSrc}"" alt=""Taneesh Logo"" onerror=""this.style.display='none';"">
                    </div>
                    <h1>Taneesh</h1>
                    <p>Tadbirlar va tanishuvlar platformasi</p>
                </div>
        
                <div class=""content"">
                    <div class=""welcome-text"">
                        Assalomu alaykum! <br>
                        <strong>{email}</strong> elektron pochtangizni tasdiqlash uchun quyidagi kodni mobil ilovamizga kiriting.
                    </div>
            
                    <div class=""code-container"">
                        <div class=""code-label"">Tasdiqlash kodi</div>
                        <div class=""verification-code"" onclick=""copyToClipboard('{verificationCode}')"" title=""Nusxa olish uchun bosing"">
                            {verificationCode}
                        </div>
                        <div class=""copy-instruction"">📋 Kodni nusxa olish uchun ustiga bosing</div>
                    </div>
            
                    <div class=""instructions"">
                        <h3>📱 Qanday qilib tasdiqlashni amalga oshirish:</h3>
                        <ol>
                            <li>Taneesh mobil ilovasini oching</li>
                            <li>""Elektron pochta orqali kirish"" tugmasini bosing</li>
                            <li>Yuqoridagi 6 xonali kodni kiriting</li>
                            <li>""Tasdiqlash"" tugmasini bosing</li>
                        </ol>
                    </div>
            
                    <div class=""app-info"">
                        <h3>🎉 Taneesh haqida</h3>
                        <p>Taneesh - bu qiziqarli tadbirlarga bannerlar ko'rsatish, yangi odamlar bilan tanishish va birgalikda tadbirlarga borish imkonini beruvchi platforma. Bizga qo'shiling va ajoyib tajribalar yarating!</p>
                    </div>
                </div>
        
                <div class=""footer"">
                    <p><strong>Taneesh jamoasi</strong></p>
                    <p>Agar savollaringiz bo'lsa, biz bilan bog'laning</p>
                    <div class=""timestamp"">
                        Yuborilgan vaqt: {DateTime.UtcNow.ToString("dd.MM.yyyy HH: mm")} UTC
                    </div>
                </div>
            </div>
    
            <script>
                function copyToClipboard(code) {{
                    if (navigator.clipboard && window.isSecureContext) {{
                        navigator.clipboard.writeText(code).then(() => {{
                            showCopySuccess();
                        }}).catch(() => {{
                            fallbackCopy(code);
                        }});
                    }} else {{
                        fallbackCopy(code);
                    }}
                }}
        
                function fallbackCopy(code) {{
                    const textArea = document.createElement('textarea');
                    textArea.value = code;
                    textArea.style.position = 'fixed';
                    textArea.style.opacity = '0';
                    document.body.appendChild(textArea);
                    textArea.focus();
                    textArea.select();
            
                    try {{
                        document.execCommand('copy');
                        showCopySuccess();
                    }} catch (err) {{
                        console.log('Copy failed');
                    }}
            
                    document.body.removeChild(textArea);
                }}
        
                function showCopySuccess() {{
                    const codeElement = document.querySelector('.verification-code');
                    const originalText = codeElement.innerHTML;
                    codeElement.innerHTML = '✅ Nusxa olindi!';
                    codeElement.style.color = '#28a745';
            
                    setTimeout(() => {{
                        codeElement.innerHTML = originalText;
                        codeElement.style.color = '#667eea';
                    }}, 2000);
                }}
            </script>
        </body>
        </html>";
    }
}