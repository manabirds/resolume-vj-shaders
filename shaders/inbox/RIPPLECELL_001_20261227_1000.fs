/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A multi-source squared-amplitude interference field snaps onto an anti-aliased diamond-square lattice, lighting discrete geometric cells across a pure black field.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 10.0,
      "MIN": 4.0,
      "MAX": 24.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uCellCollapse",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
#define TWO_PI 6.28318530718

vec3 acesApprox(vec3 x) {
    return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * TWO_PI;
    
    vec2 p = uv * uScale;
    float wave = sin(length(p + vec2(2.0, 2.0)) - t * 3.0) + sin(length(p - vec2(2.0, -2.0)) - t * 3.0);
    float sqAmp = wave * wave;
    
    vec2 grid = abs(fract(p - 0.5) - 0.5) / fwidth(p);
    float border = min(grid.x, grid.y);
    float latticeMask = smoothstep(1.5, 0.0, border) * sqAmp * uCellCollapse;
    
    vec3 col = vec3(0.0, 0.7, 1.0) * latticeMask * uGlow;
    
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum) * 1.3;
    
    gl_FragColor = vec4(col, clamp(alpha, 0.0, 1.0));
}
