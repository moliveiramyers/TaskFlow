window.userStorage = {
    saveUser: function (userId) {
        localStorage.setItem("taskflowUserId", userId);
    },

    getUser: function () {
        return localStorage.getItem("taskflowUserId");
    },

    clearUser: function () {
        localStorage.removeItem("taskflowUserId");
    }
};
