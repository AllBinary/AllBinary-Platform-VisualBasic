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

    Public Class JListSwingWorker
        Inherits SwingWorker
        Public f_jList As JList
        Public f_listModel As ListModel
    

        Public Sub New(ByVal jList As JList, ByVal listModel As ListModel)
        Me.setJList(jList)
        Me.setListModel(listModel)
        End Sub
    

        Public Overridable Overloads Function doInBackground() As Object
        Return Nothing
        End Function
    

        Public Overridable Overloads Sub done()
        Me.getJList().setModel(Me.getListModel())
        End Sub
    

        Public Overloads Function getJList() As JList
        Return Me.f_jList
        End Function
    

        Public Overloads Sub setJList(ByVal jList As JList)
        Me.f_jList = jList
        End Sub
    

        Public Overloads Function getListModel() As ListModel
        Return Me.f_listModel
        End Function
    

        Public Overloads Sub setListModel(ByVal listModel As ListModel)
        Me.f_listModel = listModel
        End Sub
    End Class

End Namespace

