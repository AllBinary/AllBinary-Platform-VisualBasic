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

    Public Class GLHolder
        Public f_isCreated As Boolean

        Private Sub jfields_GLHolder()
            Me.f_isCreated = True
        End Sub
    

        Public Sub New()
            Me.jfields_GLHolder()
        End Sub
    

        Public Overridable Overloads Sub runOnSurfaceCreated(ByVal renderer As Object)
        End Sub
    

        Public Overridable Overloads Sub runOnSurfaceChanged(ByVal renderer As Object, ByVal width As Integer, ByVal height As Integer)
        End Sub
    

        Public Overridable Overloads Sub run(ByVal renderer As Object)
        End Sub
    End Class

End Namespace

