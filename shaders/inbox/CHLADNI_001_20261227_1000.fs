/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Delicate razor-thin filaments trace pure 2D Chladni standing-wave nodal zero-crossings against pitch-black darkness, fluidly morphing intricate symmetrical resonance patterns between harmonic integer modes.",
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
#define PI 3.14159265

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale * 3.0;
    vec3 col = vec3(0.0);
    
    float t = mod(TIME * uSpeed, 8.0);
    float n = uModeN + floor(sin(t * 0.5) * 2.0);
    float m = uModeM + floor(cos(t * 0.5) * 2.0);
    
    float audioMod = pow(clamp(uAudioSub, 0.0, 1.0), 2.5);
    
    float val = 1.0 * sin(n * PI * uv.x / 3.0) * sin(m * PI * uv.y / 3.0)
              + 1.0 * sin(m * PI * uv.x / 3.0) * sin(n * PI * uv.y / 3.0);
              
    float d = abs(val);
    float line = smoothstep(uLineWidth * (1.0 + audioMod), 0.0, d);
    
    col += vec3(0.9, 0.4, 1.0) * line;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0));
}
