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

    Public Class AppletUtil
        Public Shared f_applet As Boolean

        Shared Sub New()
            AppletUtil.f_applet = False
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub setApplet()
        AppletUtil.f_applet = True
        End Sub
    

        Public Shared Overloads Function isAppletLoader(ByVal anyType As Object) As Boolean
        Return AppletUtil.f_applet
        End Function
    End Class

End Namespace

