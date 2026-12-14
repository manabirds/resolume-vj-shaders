/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "sparkleCount", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "gloss", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 }
  ]
}*/
float sdHeart(vec2 p) {
  p.x = abs(p.x);
  if (p.y + p.x > 1.0)
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.3535;
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * speed, 8.0) / 8.0) * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  vec2 p = uv * 2.0 / heartScale;
  p.y -= 0.25 + sin(t) * 0.1;
  
  float d = sdHeart(p);
  vec3 col = vec3(0.05, 0.0, 0.05);
  
  if (d < 0.0) {
    vec3 normal = normalize(vec3(p.x, p.y, sqrt(max(0.0, 1.0 - dot(p, p)))));
    vec3 lightDir = normalize(vec3(tCircle.x, tCircle.y + 0.5, 1.0));
    float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0, 0.0, 1.0)), 0.0), 16.0) * gloss;
    
    vec3 pink = mix(vec3(1.0, 0.2, 0.6), vec3(0.9, 0.4, 1.0), hueShift);
    col = pink + vec3(spec);
  }
  
  // Sparkles
  vec2 st = uv * 6.0;
  float sparkle = pow(abs(sin(st.x * 3.0 + t) * cos(st.y * 3.0 + t)), 8.0) * sparkleCount;
  col += vec3(1.0, 0.9, 0.5) * sparkle * (1.0 + audioMed);
  
  gl_FragColor = vec4(col, 1.0);
}
