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

    Public Class DisplaysUtil
        Public Shared f_instance As DisplaysUtil

        Shared Sub New()
            DisplaysUtil.f_instance = New DisplaysUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As DisplaysUtil
        Return DisplaysUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getPrimaryScreenSize() As Rectangle
        Dim dimension As Dimension = Toolkit.getDefaultToolkit().getScreenSize()
        Return New Rectangle(PointFactory.getInstance().f_ZERO_ZERO, dimension.f_width, dimension.f_height)
        End Function
    

        Public Overridable Overloads Function getScreenSizesAsRectangleArray() As Rectangle()
        Dim graphicsEnvironment As GraphicsEnvironment = GraphicsEnvironment.getLocalGraphicsEnvironment()
        Dim graphicsDeviceArray As GraphicsDevice() = graphicsEnvironment.getScreenDevices()
        Dim graphicsDevice As GraphicsDevice = Nothing
        Dim displayMode As DisplayMode = Nothing
        Dim rectangle_ As Rectangle = Nothing
        Dim size As Integer = graphicsDeviceArray.Length
        Dim rectangleArray As Rectangle() = New Rectangle((size) - 1) {}
        If True Then
        Dim index As Integer = 0
        Do While index < size
            graphicsDevice = graphicsDeviceArray(index)
            displayMode = graphicsDevice.getDisplayMode()
            rectangle_ = New Rectangle(PointFactory.getInstance().f_ZERO_ZERO, displayMode.getWidth(), displayMode.getHeight())
            rectangleArray(index) = rectangle_
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return rectangleArray
        End Function
    End Class

End Namespace

