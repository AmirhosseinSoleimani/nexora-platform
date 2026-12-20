using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Sessions.Contracts;

public interface IRefreshTokenGenerator
{
    string Generate();
}
