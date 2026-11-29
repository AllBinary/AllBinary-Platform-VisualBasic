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

    Public Class TransformInfoTemplateData
        Public f_UNCRYPTED_EXTENSION As String
        Public f_ENCRYPTED_EXTENSION As String
        Public Shared f_instance As TransformInfoTemplateData

        Shared Sub New()
            TransformInfoTemplateData.f_instance = New TransformInfoTemplateData()
        End Sub

        Private Sub jfields_TransformInfoTemplateData()
            Me.f_UNCRYPTED_EXTENSION = "xsl"
            Me.f_ENCRYPTED_EXTENSION = "abv"
        End Sub
    

        Public Shared Overloads Function getInstance() As TransformInfoTemplateData
        Return TransformInfoTemplateData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TransformInfoTemplateData()
        End Sub
    End Class

End Namespace

