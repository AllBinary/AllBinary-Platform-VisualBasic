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

    Public Class SWTProcessor
        Public f_runnable As Runnable
        Public Shared f_instance As SWTProcessor

        Shared Sub New()
            SWTProcessor.f_instance = New SWTProcessor()
        End Sub

        Private Sub jfields_SWTProcessor()
            Me.f_runnable = NullRunnable.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As SWTProcessor
        Return SWTProcessor.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_SWTProcessor()
        End Sub
    

        Public Overridable Overloads Sub process(ByVal display As EclipseDisplay)
        display.sleep()
        End Sub
    End Class

End Namespace

