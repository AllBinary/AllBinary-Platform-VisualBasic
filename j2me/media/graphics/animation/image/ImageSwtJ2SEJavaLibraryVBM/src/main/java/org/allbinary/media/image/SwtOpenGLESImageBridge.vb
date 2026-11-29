' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class SwtOpenGLESImageBridge
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function addImage(ByVal util As OpenGLUtil, ByVal image As Image) As Image
        Return util.addImage(image)
        End Function
    

        Public Shared Overloads Function isCustomScaling(ByVal util As OpenGLESImageExclusionUtil, ByVal image As Image) As Boolean
        Return util.isCustomScaling(image)
        End Function
    

        Public Shared Overloads Function getOpenGLESImage(ByVal image As Image) As OpenGLESImage
        Return CType(image, OpenGLESImage)
        End Function
    

        Public Shared Overloads Function getBitmapImage(ByVal image As OpenGLESImage) As Image
        Return image.f_openGLBitmap.getImage()
        End Function
    

        Public Shared Overloads Function asImage(ByVal image As OpenGLESImage) As Image
        Return image
        End Function
    End Class

End Namespace

