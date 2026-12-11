/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpScale", "TYPE": "float", "DEFAULT": 3.2, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "flowIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "paletteTone", "TYPE": "color", "DEFAULT": [0.95, 0.1, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) / 8.0;
  float loopTheta = loopTime * 6.2831853;
  
  vec2 tCirc1 = vec2(cos(loopTheta), sin(loopTheta));
  vec2 tCirc2 = vec2(sin(loopTheta * 2.0), cos(loopTheta * 2.0));
  
  float r = length(uv);
  float angle = atan(uv.y, uv.x) + vortexTwist * exp(-r * 1.5);
  vec2 p = vec2(cos(angle), sin(angle)) * r * warpScale;
  
  vec2 q = vec2(0.0);
  q.x = sin(p.x + tCirc1.x * 1.2) + cos(p.y + tCirc1.y * 1.4);
  q.y = cos(p.x - tCirc1.y * 1.3) + sin(p.y + tCirc1.x * 1.1);
  
  vec2 warp = vec2(
    sin(p.x + flowIntensity * q.x + tCirc2.x),
    cos(p.y + flowIntensity * q.y + tCirc2.y)
  );
  
  float field = sin(warp.x * 3.14159) * cos(warp.y * 3.14159);
  field += (audioBass * 0.4) * sin(r * 10.0 - loopTheta * 3.0);
  field = (field + 1.0) * 0.5;
  field = pow(field, contrast);
  
  float hue = fract(paletteTone.r + hueShift + field * 0.55 + r * 0.25);
  vec3 colA = hsv2rgb(vec3(hue, 0.9, 0.95));
  vec3 colB = hsv2rgb(vec3(fract(hue + 0.35), 0.8, 0.85));
  vec3 col = mix(colA, colB, sin(field * 3.14159));
  
  col *= 0.75 + 0.25 * cos(field * 6.2831853);
  col = clamp(col, 0.0, 1.0);
  
  gl_FragColor = vec4(col, 1.0);
}
