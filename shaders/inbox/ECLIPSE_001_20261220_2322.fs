/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uRadius",
      "TYPE": "float",
      "DEFAULT": 0.28,
      "MIN": 0.1,
      "MAX": 0.5
    },
    {
      "NAME": "uSwirl",
      "TYPE": "float",
      "DEFAULT": 1.8,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uCorona",
      "TYPE": "float",
      "DEFAULT": 7.5,
      "MIN": 2.0,
      "MAX": 20.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed * 0.5, 8.0) * 0.785398;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  theta += uSwirl / max(r, 0.05) - t * 1.5 + tCircle.x * 0.1;
  
  float audioFlare = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 2.0;
  float coronaFalloff = exp(-abs(r - uRadius) * (uCorona - audioFlare));
  
  float diskPattern = sin(theta * 8.0 + r * 15.0) * 0.5 + 0.5;
  diskPattern *= smoothstep(uRadius, uRadius + 0.4, r);
  
  vec3 col = vec3(0.0);
  vec3 plasmaCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.8, 0.2), sin(theta * 2.0 + t) * 0.5 + 0.5);
  
  col += plasmaCol * coronaFalloff * 2.0;
  col += vec3(1.0, 0.9, 0.7) * diskPattern * coronaFalloff;
  
  float horizonMask = smoothstep(uRadius, uRadius + 0.02, r);
  col *= horizonMask;
  
  col = (1.0 - exp(-col * 1.3));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
