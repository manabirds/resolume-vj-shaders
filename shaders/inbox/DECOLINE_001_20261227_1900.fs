/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Sleek futuristic Art Deco architectural line art frames a wide pitch-black center logo safe zone with stepped golden geometric arches. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 },
    { "NAME": "uStepCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.1, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
  float loopProgress = mod(TIME * speed * 0.1, 1.0);
  float t = loopProgress * 2.0 * PI;
  
  if(abs(uv.x) < uCenterGap && uv.y < uCenterGap && uv.y > -uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  vec2 p = abs(uv);
  float d = 10.0;
  
  for(float i = 0.0; i < 6.0; i++) {
    if(i >= uStepCount) break;
    float boxDist = max(p.x - (0.3 + i * 0.08), p.y - (0.4 + i * 0.06));
    d = min(d, abs(boxDist));
  }
  
  float line = smoothstep(0.015, 0.0, d);
  float pulse = sin(t + uv.y * 5.0) * 0.5 + 0.5;
  
  vec3 col = 0.5 + 0.5 * cos(2.0 * PI * (vec3(1.0, 0.8, 0.4) * hueShift + vec3(0.0, 0.33, 0.67)));
  col *= line * (pulse + 0.5);
  
  col = (1.0 - exp(-col * 1.3));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col * alpha, alpha);
}
