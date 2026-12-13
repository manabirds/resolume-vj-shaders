/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "gearTeeth",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 16.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.1,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.1,
      "MAX": 1.5
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float gearAngle = a + tCircle.x;
  float gear = smoothstep(0.35, 0.4, r + sin(gearAngle * gearTeeth) * 0.05);
  float innerGear = smoothstep(0.2, 0.25, r + cos(gearAngle * -gearTeeth + tCircle.y) * 0.04);
  
  float core = smoothstep(0.15, 0.05, r);
  
  vec3 col = vec3(0.0);
  vec3 metal = vec3(0.7, 0.8, 0.9) * (1.0 - gear * 0.6);
  vec3 plasma = vec3(1.0, 0.4, 0.1) * (1.0 + audioBass * 2.0);
  
  col += metal * (gear - innerGear);
  col += plasma * core * glowIntensity;
  col += vec3(0.0, 0.8, 1.0) * (1.0 - smoothstep(0.0, 0.02, abs(r - 0.3)));
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
