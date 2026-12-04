' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2002 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot 
'   
Namespace AllBinary

    Public Class IdGeneratorEntityFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As IdGeneratorEntityInterface
        Try
            Return CType(New IdGeneratorEntity(), IdGeneratorEntityInterface)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            logUtil_.put(commonStrings_.f_EXCEPTION, "ServerLicenseRequestEntityFactory", commonStrings_.f_GET_INSTANCE, e)
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

