/*{ "ISFVSN": "2.0", "CREDIT": "VJ Shader", "CATEGORIES": [ "Effect" ], "INPUTS": [ { "NAME": "inputImage", "TYPE": "image" }, { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "splitAmount", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.1 }, { "NAME": "kaleoCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 } ] }*/
void main() {
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 center = uv - 0.5;
  float r = length(center);
  float a = atan(center.y, center.x);
  float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float angleStep = 6.2831853 / kaleoCount;
  a = mod(a, angleStep);
  a = abs(a - angleStep * 0.5);
  vec2 st = vec2(cos(a), sin(a)) * r * zoom;
  float audioBoost = pow(clamp(audioBass, 0.0, 1.0), 2.5) * 0.05;
  vec2 redUV = st + 0.5 + vec2(splitAmount + audioBoost, 0.0);
  vec2 greenUV = st + 0.5;
  vec2 blueUV = st + 0.5 - vec2(splitAmount + audioBoost, 0.0);
  float rc = IMG_NORM_PIXEL(inputImage, clamp(redUV, 0.0, 1.0)).r;
  float gc = IMG_NORM_PIXEL(inputImage, clamp(greenUV, 0.0, 1.0)).g;
  float bc = IMG_NORM_PIXEL(inputImage, clamp(blueUV, 0.0, 1.0)).b;
  vec3 col = vec3(rc, gc, bc);
  col += vec3(0.05 * sin(t));
  gl_FragColor = vec4(col, 1.0);
}
