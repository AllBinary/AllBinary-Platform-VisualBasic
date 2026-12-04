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

    Public Class ChoiceGroupImageUtil
        Public Shared f_instance As ChoiceGroupImageUtil

        Shared Sub New()
            ChoiceGroupImageUtil.f_instance = New ChoiceGroupImageUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ChoiceGroupImageUtil
        Return ChoiceGroupImageUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub init()
        Dim features_ As Features = Features.getInstance()
        Dim choiceGroupFactory As ChoiceGroupImageFactory = ChoiceGroupImageFactory.getInstance()
        Dim imageArray As Image() = choiceGroupFactory.getImageArray()
        If features_.isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL) Then
            Dim preResourceImageUtil_ As PreResourceImageUtil = PreResourceImageUtil.getInstance()
            Dim size As Integer = imageArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                imageArray(index) = preResourceImageUtil_.encapsulate(imageArray(index))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            choiceGroupFactory.init(imageArray)
        End If
        End Sub
    

        Public Overridable Overloads Sub update(ByVal gl_ As GL)
        Dim features_ As Features = Features.getInstance()
        Dim choiceGroupFactory As ChoiceGroupImageFactory = ChoiceGroupImageFactory.getInstance()
        Dim imageArray As Image() = choiceGroupFactory.getImageArray()
        If features_.isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL) Then
            Dim preResourceImageUtil_ As PreResourceImageUtil = PreResourceImageUtil.getInstance()
            Dim size As Integer = imageArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                preResourceImageUtil_.updateGL(gl_, imageArray(index))
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
        End If
        choiceGroupFactory.init(imageArray)
        End Sub
    

        Public Overridable Overloads Sub update(ByVal graphics_ As Graphics)
        Dim features_ As Features = Features.getInstance()
        Dim choiceGroupFactory As ChoiceGroupImageFactory = ChoiceGroupImageFactory.getInstance()
        Dim imageArray As Image() = choiceGroupFactory.getImageArray()
        If features_.isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL) Then
            Dim preResourceImageUtil_ As PreResourceImageUtil = PreResourceImageUtil.getInstance()
            Dim size As Integer = imageArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                preResourceImageUtil_.update(graphics_, imageArray(index))
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
        End If
        choiceGroupFactory.init(imageArray)
        End Sub
    End Class

End Namespace

