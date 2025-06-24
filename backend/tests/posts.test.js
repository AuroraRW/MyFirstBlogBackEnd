const request = require('supertest');
const app = require('../app');

describe('POST /posts', () => {
  it('should create post when title and description are valid', async () => {
    const res = await request(app)
      .post('/posts')
      .send({ title: 'Hello', description: 'World' });

    expect(res.statusCode).toBe(201);
    expect(res.body.post).toEqual({ title: 'Hello', description: 'World' });
  });

  it('should fail when title is blank', async () => {
    const res = await request(app)
      .post('/posts')
      .send({ title: '', description: 'No title' });

    expect(res.statusCode).toBe(400);
    expect(res.body.errors).toContain('Title cannot be blank');
  });
});
