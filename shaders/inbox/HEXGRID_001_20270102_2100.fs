/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "A vast field of glowing hexagonal honeycombs lights up in rhythmic concentric shockwaves across the plane.",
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
      "DEFAULT": 7.0,
      "MIN": 3.0,
      "MAX": 18.0
    },
    {
      "NAME": "uEdgeWidth",
      "TYPE": "float",
      "DEFAULT": 0.04,
      "MIN": 0.01,
      "MAX": 0.12
    },
    {
      "NAME": "uWaveMode",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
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
#ifdef GL_ES
precision mediump float;
#endif

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  vec2 p = uv * uScale;
  vec2 q = vec2(p.x * 1.1547, p.y + p.x * 0.5773);
  vec2 ip = floor(q);
  vec2 fp = fract(q);
  
  float hexDist = max(abs(fp.x - fp.y), max(fp.x, fp.y));
  float edge = smoothstep(uEdgeWidth, 0.0, abs(hexDist - 0.5));
  
  float wave = sin(length(uv) * 10.0 - t * 3.0 + audio * 3.0);
  
  vec3 col = mix(vec3(0.0, 0.5, 1.0), vec3(1.0, 0.0, 0.8), wave * 0.5 + 0.5);
  col *= edge * (1.0 + audio * 2.0);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
