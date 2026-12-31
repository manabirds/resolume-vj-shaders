/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Chladni 2D standing-wave resonance filaments form intricate geometric nodal patterns across a vibrating plate simulation on a black field.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uModeN",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 12.0
    },
    {
      "NAME": "uModeM",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 12.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uLineWidth",
      "TYPE": "float",
      "DEFAULT": 0.03,
      "MIN": 0.005,
      "MAX": 0.1
    },
    {
      "NAME": "uAudioSub",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = uv * uScale * 3.14159265;
    
    float t = TIME * uSpeed;
    float beat = pow(clamp(uAudioSub, 0.0, 1.0), 2.5);
    
    float n = uModeN + sin(t * 0.2) * 1.0;
    float m = uModeM + cos(t * 0.3) * 1.0;
    
    float f = 1.0 * sin(n * p.x) * sin(m * p.y) + 1.0 * sin(m * p.x) * sin(n * p.y);
    
    float d = abs(f) / (length(vec2(n * cos(n * p.x) * sin(m * p.y), m * sin(n * p.x) * cos(m * p.y))) + 1e-4);
    float lineMask = smoothstep(uLineWidth + beat * 0.02, 0.0, d);
    
    vec3 col = vec3(0.0, 0.85, 1.0) * lineMask * (1.0 + beat * 2.0);
    col += vec3(0.9, 0.2, 0.9) * lineMask * 0.5;
    
    col = col / (1.0 + col);
    col *= smoothstep(0.02, 0.08, length(col));
    
    gl_FragColor = vec4(col, clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0));
}
