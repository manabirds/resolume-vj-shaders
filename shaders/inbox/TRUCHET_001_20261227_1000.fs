/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Thin islands of deterministic dual-arc Truchet conduits float cleanly across generous pitch-black cutouts, steering opposing luminous pulse trains smoothly around endless curved loops.",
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
      "MAX": 1.0},
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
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
    vec3 col = vec3(0.0);
    
    float t = mod(TIME * uSpeed, 8.0);
    vec2 st = uv * uScale;
    vec2 id = floor(st);
    vec2 gv = fract(st) - 0.5;
    
    float h = hash21(id);
    if (h > 0.5) gv.x *= -1.0;
    
    float d1 = abs(length(gv - 0.5) - 0.5);
    float d2 = abs(length(gv + 0.5) - 0.5);
    float d = min(d1, d2);
    
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float pulse = sin(d * 10.0 - t * 3.14159) * 0.5 + 0.5;
    
    float line = smoothstep(uLineWidth, uLineWidth * 0.5, d);
    col += vec3(0.0, 0.8, 1.0) * line * (0.5 + pulse * (0.5 + audioMod));
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
