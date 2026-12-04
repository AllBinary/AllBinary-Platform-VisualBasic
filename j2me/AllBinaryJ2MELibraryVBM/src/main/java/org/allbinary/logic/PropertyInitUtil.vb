' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2026 AllBinary 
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

    Public Class PropertyInitUtil
        Public Shared f_instance As PropertyInitUtil

        Shared Sub New()
            PropertyInitUtil.f_instance = New PropertyInitUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal value As Integer) As PropertyInitUtil
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        logUtil_.putF(JR.toString(New StringMaker().append("PropertyInitUtil: ").appendint(value)), logUtil_, commonStrings_.f_CONSTRUCTOR)
        Return PropertyInitUtil.f_instance
        End Function
    End Class

End Namespace

