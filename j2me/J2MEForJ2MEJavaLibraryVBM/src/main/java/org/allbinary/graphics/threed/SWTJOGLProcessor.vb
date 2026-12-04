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

    Public Class SWTJOGLProcessor
        Implements Runnable
        Public Shared f_instance As SWTJOGLProcessor

        Shared Sub New()
            SWTJOGLProcessor.f_instance = New SWTJOGLProcessor()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As SWTJOGLProcessor
        Return SWTJOGLProcessor.f_instance
        End Function
    

        Public Overridable Overloads Sub init(ByVal display_ As Object, ByVal comp As Object)
        End Sub
    

        Public Overridable Overloads Function isHolderCreated() As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Sub setRenderer(ByVal renderer_ As Object)
        End Sub
    

        Public Overridable Overloads Function isJOGL() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub createSurface()
        End Sub
    

        Public Overridable Overloads Sub onSurfaceCreated()
        End Sub
    

        Public Overridable Overloads Sub onSurfaceChangedForEvent(ByVal [event] As Object)
        End Sub
    

        Public Overridable Overloads Sub onSurfaceChanged()
        End Sub
    

        Public Overridable Overloads Sub onSurfaceChangedWH(ByVal width As Integer, ByVal height As Integer)
        End Sub
    

        Public Overridable Overloads Sub addListener()
        End Sub
    

        Public Overridable Overloads Sub addListeners(ByVal midlet_ As MIDlet)
        End Sub
    

        Public Overridable Overloads Sub run()
        End Sub
    

        Public Overridable Overloads Sub clear()
        End Sub
    

        Public Overridable Overloads Sub setCustom(ByVal width As Integer, ByVal height As Integer, ByVal ratio As Single)
        End Sub
    

        Public Overridable Overloads Sub setRatioProcessor(ByVal ratioProcessor_ As RatioProcessor)
        End Sub
    

        Public Overridable Overloads Function isPortraitRatioProcessor() As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function charWidth(ByVal font_ As Font, ByVal ch As Char) As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function charsWidth(ByVal font_ As Font, ByVal ch As Char(), ByVal offset As Integer, ByVal length As Integer) As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function stringWidth(ByVal font_ As Font, ByVal str As String) As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function substringWidth(ByVal font_ As Font, ByVal str As String, ByVal offset As Integer, ByVal len As Integer) As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

End Namespace

