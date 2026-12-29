/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Fierce electrical arc discharge veins branch erratically across a central focal point, snapping with jagged high-voltage purple and blue plasma forks. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

float noise(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float fbm(vec2 p) {
  float f = 0.0;
  float w = 0.5;
  for(int i = 0; i < 4; i++) {
    f += w * noise(p);
    p *= 2.0;
    w *= 0.5;
  }
  return f;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
  float loopProgress = mod(TIME * speed * 0.1, 1.0);
  float t = loopProgress * 2.0 * PI;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  a = mod(a, 2.0 * PI / uSymmetry) - PI / uSymmetry;
  uv = vec2(cos(a), sin(a)) * r;
  
  uv *= uScale;
  vec2 q = uv + vec2(fbm(uv + t), fbm(uv - t));
  
  float f = 1.0 - abs(sin(q.x * uTightness + q.y * uTightness + t * 3.0));
  f = pow(f, 4.0);
  
  vec3 baseCol = 0.5 + 0.5 * cos(2.0 * PI * (vec3(0.3, 0.6, 1.0) * hueShift + vec3(0.0, 0.33, 0.67)));
  vec3 col = baseCol * f * (1.0 / (r + 0.2));
  
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col * alpha, alpha);
}
