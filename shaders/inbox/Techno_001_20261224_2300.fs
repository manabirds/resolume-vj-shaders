/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Industrial brutalist structure with glowing metallic pillars and laser highlights.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0,
      "MAX": 3
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 3
    },
    {
      "NAME": "metalReflect",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.1,
      "MAX": 2
    },
    {
      "NAME": "glow",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0.2,
      "MAX": 2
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
    uv *= scale;
    float t = mod(TIME * speed, 8.0) * 0.785398;
    vec2 p = uv;
    float dBox = max(abs(p.x) - 0.45, abs(p.y) - 0.45);
    float dInner = max(abs(p.x) - 0.35, abs(p.y) - 0.35);
    float frame = max(dBox, -dInner);
    float audioMod = pow(clamp(audioBass, 0.0, 1.0), 2.5);
    float gateOffset = 0.05 * sin(t + audioMod);
    float dGate = max(abs(p.x + gateOffset) - 0.03, abs(p.y) - 0.4);
    float dTruss = abs(mod(p.x * 10.0 + t, 1.0) - 0.5);
    float structure = min(frame, dGate);
    vec3 col = vec3(0.0);
    if (structure < 0.02) {
        float normalShade = 0.5 + 0.5 * cos(p.x * 10.0 + p.y * 10.0);
        col = vec3(0.15, 0.18, 0.22) * normalShade * metalReflect;
        col += vec3(0.0, 0.8, 1.0) * glow * (1.0 + audioMod);
    }
    if (dGate < 0.01) {
        col += vec3(1.0, 0.1, 0.2) * 2.0 * glow;
    }
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
