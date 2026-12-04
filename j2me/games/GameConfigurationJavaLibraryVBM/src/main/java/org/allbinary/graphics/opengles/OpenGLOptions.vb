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

    Public Class OpenGLOptions

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub init()
        Dim openGLFeatureFactory_ As OpenGLFeatureFactory = OpenGLFeatureFactory.getInstance()
        If Features.getInstance().isFeature(openGLFeatureFactory_.f_OPENGL_OPTIONS) Then
            Dim openGLMultipleList As BasicArrayList = New BasicArrayListD()
            openGLMultipleList.add(openGLFeatureFactory_.f_OPENGL)
            GameFeatureChoiceGroups.getMultipleInstance().add("OpenGL (Complete Restart)", openGLMultipleList)
            Dim openGLVersionSelectorMultipleList As BasicArrayList = New BasicArrayListD()
            openGLVersionSelectorMultipleList.add(openGLFeatureFactory_.f_OPENGL_AUTO_SELECT)
            openGLVersionSelectorMultipleList.add(openGLFeatureFactory_.f_OPENGL_MINIMUM)
            GameFeatureChoiceGroups.getExclusiveInstance().add("OpenGL Version Selector", openGLVersionSelectorMultipleList)
            Dim openGLImageColorMultipleList As BasicArrayList = New BasicArrayListD()
            openGLImageColorMultipleList.add(openGLFeatureFactory_.f_IMAGE_COLOR_DEPTH_4444)
            openGLImageColorMultipleList.add(openGLFeatureFactory_.f_IMAGE_COLOR_DEPTH_8888)
            GameFeatureChoiceGroups.getExclusiveInstance().add("OpenGL Image Color RGBA", openGLImageColorMultipleList)
        End If
        End Sub
    End Class

End Namespace

