' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class ClientInformationFactory

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance() As ClientInformation
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        logUtil_.putF(commonStrings_.f_NOT_IMPLEMENTED, Me, commonStrings_.f_GET_INSTANCE)
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Return New ClientInformation(stringUtil_.f_NULL_STRING, stringUtil_.f_NULL_STRING, stringUtil_.f_NULL_STRING, stringUtil_.f_NULL_STRING)
        End Function
    End Class

End Namespace

