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

    Public Class PlatformImage

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getImage(ByVal graphicsSurface2 As Object) As Object
        Return NullImage.f_NULL_IMAGE
        End Function
    

        Public Overridable Overloads Function getSurfaceWidth(ByVal graphicsSurface2 As Object, ByVal width As Integer) As Integer
        Return width
        End Function
    

        Public Overridable Overloads Function getSurfaceHeight(ByVal graphicsSurface2 As Object, ByVal height As Integer) As Integer
        Return height
        End Function
    

        Public Overridable Overloads Function getWidth(ByVal image_ As Image, ByVal width As Integer) As Integer
        Return width
        End Function
    

        Public Overridable Overloads Function getHeight(ByVal image_ As Image, ByVal height As Integer) As Integer
        Return height
        End Function
    

        Public Overridable Overloads Function getGraphics(ByVal graphicsSurface As Object, ByVal width As Integer, ByVal height As Integer, ByVal image_ As Image) As Graphics
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub drawImage(ByVal image_ As Image, ByVal x As Integer, ByVal y As Integer, ByVal anchor As Integer, ByVal g2 As Graphics, ByVal g As Object)
        End Sub
    

        Public Overridable Overloads Sub drawRegion(ByVal image_ As Image, ByVal x_src As Integer, ByVal y_src As Integer, ByVal width As Integer, ByVal height As Integer, ByVal transform As Integer, ByVal x_dst As Integer, ByVal y_dst As Integer, ByVal anchor As Integer, ByVal g As Graphics)
        End Sub
    

        Public Overridable Overloads Sub getRGB(ByVal argb As Integer(), ByVal offset As Integer, ByVal scanlength As Integer, ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer, ByVal image_ As Image)
        End Sub
    

        Public Overridable Overloads Sub setRGB(ByVal argb As Integer(), ByVal offset As Integer, ByVal scanlength As Integer, ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer, ByVal image_ As Image)
        End Sub
    

        Public Overridable Overloads Function getData(ByVal image_ As Image) As Integer()
        Return NullUtil.getInstance().f_NULL_INT_ARRAY
        End Function
    End Class

End Namespace

