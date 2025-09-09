class ResetPasswordDto {
    constructor(username = "", newPassword = "") {
      this.username = username;
      this.newPassword = newPassword;
    }
}

export default ResetPasswordDto;