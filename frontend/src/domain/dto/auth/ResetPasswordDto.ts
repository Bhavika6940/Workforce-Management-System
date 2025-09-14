class ResetPasswordDto {
    username: string;
    newPassword: string;
    constructor(username = "", newPassword = "") {
      this.username = username;
      this.newPassword = newPassword;
    }
}

export default ResetPasswordDto;