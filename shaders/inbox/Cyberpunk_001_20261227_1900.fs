/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Massive volumetric neon portal frames pulse to heavy electronic beats while thick laser ribbons cascade down the sides of the massive stage. [Layer4 / Main Visual]",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uDepth", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
  float loopProgress = mod(TIME * speed * 0.2, 1.0);
  float t = loopProgress * 2.0 * PI;
  
  uv *= uScale;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float tunnel = fract(1.0 / (r + 0.1) + t * uDepth);
  float portal = smoothstep(0.48, 0.5, abs(tunnel - 0.5));
  
  vec3 col = 0.5 + 0.5 * cos(2.0 * PI * (vec3(0.9, 0.2, 0.6) * (hueShift + r * 0.2) + vec3(0.0, 0.33, 0.67)));
  col *= (1.0 - portal) * (2.0 / (r + 0.5));
  
  gl_FragColor = vec4(col, 1.0);
}
