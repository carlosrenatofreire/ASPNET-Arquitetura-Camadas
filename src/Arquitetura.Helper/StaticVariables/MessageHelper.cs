namespace Arquitetura.Helper.StaticVariables
{
    public static class MessageHelper
    {
        // ─── Validações Genéricas ──────────────────────────────────────────
        public static string Required()
            => "O campo {PropertyName} é obrigatório.";

        public static string MaxLength()
            => "O campo {PropertyName} deve ter no máximo {MaxLength} caracteres.";

        public static string MinLength()
            => "O campo {PropertyName} deve ter no mínimo {MinLength} caracteres.";

        public static string MinMaxLength()
            => "O campo {PropertyName} deve ter entre {MinLength} e {MaxLength} caracteres.";

        public static string InvalidEmail()
            => "O campo {PropertyName} não é um e-mail válido.";

        public static string InvalidValue()
            => "O campo {PropertyName} contém um valor inválido.";

        public static string MustBePositive()
            => "O campo {PropertyName} deve ser superior a zero.";

        public static string MustNotBeNegative()
            => "O campo {PropertyName} não pode ser negativo.";

        public static string RangeBetween(int min, int max)
            => $"O campo {{PropertyName}} deve estar entre {min} e {max}.";

        // ─── Validações de Data ────────────────────────────────────────────
        public static string EndDateMustBeAfterStartDate()
            => "A data de fim deve ser posterior à data de início.";

        // ─── Validações de Viatura ─────────────────────────────────────────
        public static string VehicleManufactureYearMin()
            => $"O campo {{PropertyName}} deve ser superior a {GeneralVariableHelper.VehicleMinManufactureYear}.";

        public static string VehicleManufactureYearMax()
            => "O campo {PropertyName} não pode ser superior ao próximo ano.";

        // ─── Validações de Contrato ────────────────────────────────────────
        public static string ContractEndMileageMustBeGreaterOrEqual()
            => "A quilometragem final deve ser igual ou superior à inicial.";

        public static string ContractStatusInvalid()
            => $"O campo {{PropertyName}} deve ser '{GeneralVariableHelper.ContractStatusActive}', " +
               $"'{GeneralVariableHelper.ContractStatusClosed}' ou " +
               $"'{GeneralVariableHelper.ContractStatusCanceled}'.";

        // ─── Erros de Criptografia (AesCryptoService) ─────────────────────
        public static string AesKeyInvalid()
            => $"AES key must be {GeneralVariableHelper.AesKeyRequiredBytes} bytes (256 bits).";

        public static string HmacKeyInvalid()
            => $"HMAC key must be at least {GeneralVariableHelper.HmacKeyMinBytes} bytes.";

        public static string EncryptedDataInvalid()
            => "Invalid encrypted data format.";

        public static string HmacValidationFailed()
            => "HMAC validation failed.";

        // ─── Erros de Serviço ──────────────────────────────────────────────
        public static string SmtpError(string details)
            => $"Erro SMTP: {details}";

        public static string EmailSendError(string details)
            => $"Erro ao enviar e-mail: {details}";

        // ─── Erros de Domínio (Serviços) ──────────────────────────────────
        public static string NotFound(string entity)
            => $"{entity} não encontrado(a).";

        public static string AlreadyExists(string entity)
            => $"{entity} já existe no sistema.";

        public static string OperationFailed(string operation)
            => $"Falha ao executar a operação: {operation}.";

        public static string InvalidState(string entity, string expectedState)
            => $"{entity} não se encontra no estado '{expectedState}' necessário para esta operação.";

        public static string ForeignKeyConflict(string entity, string related)
            => $"Não é possível remover {entity} pois está associado(a) a {related}.";

        // ─── Erros de Request (Controllers) ──────────────────────────────
        public static string IdMismatch()
            => "O id informado não é o mesmo que foi passado na query.";

        public static string DateRangeInvalid()
            => "A data de início não pode ser superior à data de fim.";

        // ─── Mensagens de Password ─────────────────────────────────────────
        public static string PasswordChanged()
            => "Password alterada com sucesso.";

        public static string PasswordInvalid()
            => "A password atual é inválida.";

        // ─── Mensagens de Auditoria ────────────────────────────────────────
        public static string AuditAdded(string entityLabel)
            => $"O {entityLabel.ToUpper()} foi adicionado com sucesso!";

        public static string AuditUpdated(string oldLabel, string newLabel, string performedBy)
            => $"O {oldLabel.ToUpper()} foi alterado para {newLabel.ToUpper()} por {performedBy}.";

        public static string AuditRemoved(string entityLabel, string performedBy)
            => $"O {entityLabel.ToUpper()} foi removido com sucesso por {performedBy}.";

        public static string AuditActivated(string entityLabel, string performedBy)
            => $"O {entityLabel.ToUpper()} foi activado por {performedBy}.";

        public static string AuditDeactivated(string entityLabel, string performedBy)
            => $"O {entityLabel.ToUpper()} foi desactivado por {performedBy}.";
    }
}
