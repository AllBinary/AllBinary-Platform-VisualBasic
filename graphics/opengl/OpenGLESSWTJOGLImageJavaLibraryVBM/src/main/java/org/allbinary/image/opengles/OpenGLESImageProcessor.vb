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

    Public Class OpenGLESImageProcessor
        Public Shared f_instance As OpenGLESImageProcessor

        Shared Sub New()
            OpenGLESImageProcessor.f_instance = New OpenGLESImageProcessor()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLESImageProcessor
        Return OpenGLESImageProcessor.f_instance
        End Function
    

        Public Overridable Overloads Sub translate(ByVal gl_ As GL10, ByVal translateX As Single, ByVal translateY As Single)
        gl_.glTranslatef(translateX, translateY, 0)
        End Sub
    

        Public Overridable Overloads Sub rotate(ByVal gl_ As GL10, ByVal angle As Single)
        gl_.glRotatef(-(angle), 0, 0, 1)
        End Sub
    

        Public Overridable Overloads Sub scale(ByVal gl_ As GL10, ByVal scaleX As Single, ByVal scaleY As Single)
        gl_.glScalef(scaleX, scaleY, 1)
        End Sub
    

        Public Overridable Overloads Sub colorMask(ByVal gl_ As GL10, ByVal red As Single, ByVal green As Single, ByVal blue As Single, ByVal alpha As Single)
        End Sub
    End Class

End Namespace

