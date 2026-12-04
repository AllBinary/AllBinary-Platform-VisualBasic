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
    

        Public Shared Overloads Function addImage(ByVal util As OpenGLUtil, ByVal image_ As Image) As Image
        Return util.addImage(image_)
        End Function
    

        Public Shared Overloads Function isCustomScaling(ByVal util As OpenGLESImageExclusionUtil, ByVal image_ As Image) As Boolean
        Return util.isCustomScaling(image_)
        End Function
    

        Public Shared Overloads Function getOpenGLESImage(ByVal image_ As Image) As OpenGLESImage
        Return CType(image_, OpenGLESImage)
        End Function
    

        Public Shared Overloads Function getBitmapImage(ByVal image_ As OpenGLESImage) As Image
        Return image_.f_openGLBitmap.getImage()
        End Function
    

        Public Shared Overloads Function asImage(ByVal image_ As OpenGLESImage) As Image
        Return image_
        End Function
    End Class

End Namespace

