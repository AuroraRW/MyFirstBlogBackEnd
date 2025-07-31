const express = require('express');
const router = express.Router();

router.post('/', (req, res) => {
  const { title, description } = req.body;

  if (!title || title.trim() === '') {
    return res.status(400).json({ errors: ['Title cannot be blank'] });
  }

  return res.status(201).json({ post: { title, description } });
});

module.exports = router;
