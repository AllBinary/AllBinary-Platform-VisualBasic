' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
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

    Public Class LicenseUtil
        Public Shared f_instance As LicenseUtil

        Shared Sub New()
            LicenseUtil.f_instance = New LicenseUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As LicenseUtil
        Return LicenseUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub init()
        End Sub
    

        Public Overridable Overloads Function isRunning() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub setRunning(ByVal running As Boolean)
        End Sub
    

        Public Overridable Overloads Function shouldWait(ByVal commandListener_ As CommandListener) As Boolean
        Return Me.isRunning()
        End Function
    End Class

End Namespace

