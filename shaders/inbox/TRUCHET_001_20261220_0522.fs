/*{
  "ISFVSN": "2.0",
  "VSN": "1.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing Truchet tile dual-arc circuits on pure black background",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 2.0,
      "MAX": 24.0
    },
    {
      "NAME": "uLineWidth",
      "TYPE": "float",
      "DEFAULT": 0.06,
      "MIN": 0.01,
      "MAX": 0.18
    },
    {
      "NAME": "uMultiScale",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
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
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.8, 1.0, 1.0]
    }
  ]
}*/
float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 st = uv * uScale + tCircle * 0.5;
    vec2 gv = fract(st) - 0.5;
    vec2 id = floor(st);
    
    float n = hash21(id);
    if (n < 0.5) gv.x *= -1.0;
    
    float d1 = abs(length(gv - 0.5) - 0.5);
    float d2 = abs(length(gv + 0.5) - 0.5);
    float d = min(d1, d2);
    
    float st2 = uv * (uScale * 0.5) - tCircle * 0.3;
    vec2 gv2 = fract(st2) - 0.5;
    vec2 id2 = floor(st2);
    float n2 = hash21(id2 + 10.0);
    if (n2 < 0.5) gv2.x *= -1.0;
    float d3 = min(abs(length(gv2 - 0.5) - 0.5), abs(length(gv2 + 0.5) - 0.5));
    
    float combinedD = mix(d, min(d, d3), uMultiScale);
    
    float angle = atan(gv.y, gv.x);
    float pulse = sin(angle * 4.0 - TIME * uSpeed * 3.0 + tCircle.x * 6.28318);
    float audioMod = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    
    float luma = smoothstep(uLineWidth, uLineWidth - 0.02, combinedD);
    luma *= (0.5 + 0.5 * pulse) * (1.0 + audioMod * 2.0);
    
    luma = smoothstep(0.02, 0.08, luma);
    
    vec3 col = primaryColor.rgb * luma * 1.5;
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
