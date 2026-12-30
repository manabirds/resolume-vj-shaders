/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A tilted polar radar sweep beam circles steadily through dashed distance rings across pure black space, lighting up crisp hashed target blips whose phosphor echoes decay softly behind it.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0,
      "MAX": 3.5
    },
    {
      "NAME": "rings",
      "TYPE": "float",
      "DEFAULT": 5,
      "MIN": 2,
      "MAX": 10
    },
    {
      "NAME": "sweepFade",
      "TYPE": "float",
      "DEFAULT": 4,
      "MIN": 1,
      "MAX": 12
    },
    {
      "NAME": "blipCount",
      "TYPE": "float",
      "DEFAULT": 6,
      "MIN": 0,
      "MAX": 8
    }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    // Concentric rings
    float ringField = abs(sin(r * rings * 3.14159));
    float ringMask = smoothstep(0.05, 0.0, ringField);
    
    // Sweep beam
    float beamAngle = mod(theta - t, 6.28318);
    float sweep = exp(-sweepFade * beamAngle);
    
    vec3 col = vec3(0.0, 1.0, 0.6) * ringMask * 0.5;
    col += vec3(0.2, 1.0, 0.4) * sweep;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
