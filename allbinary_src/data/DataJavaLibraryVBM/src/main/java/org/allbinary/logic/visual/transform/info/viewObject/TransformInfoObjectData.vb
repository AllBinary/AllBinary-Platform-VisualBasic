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

    Public Class TransformInfoObjectData
        Public f_UNCRYPTED_EXTENSION As String
        Public f_ENCRYPTED_EXTENSION As String
        Public Shared f_instance As TransformInfoObjectData

        Shared Sub New()
            TransformInfoObjectData.f_instance = New TransformInfoObjectData()
        End Sub

        Private Sub jfields_TransformInfoObjectData()
            Me.f_UNCRYPTED_EXTENSION = "class"
            Me.f_ENCRYPTED_EXTENSION = "abw"
        End Sub
    

        Public Shared Overloads Function getInstance() As TransformInfoObjectData
        Return TransformInfoObjectData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TransformInfoObjectData()
        End Sub
    End Class

End Namespace

