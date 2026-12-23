/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Gielis Superformula geometric emblem with concentric contour rings.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.2,
      "MIN": 0.8,
      "MAX": 5.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.01,
      "MIN": 0.002,
      "MAX": 0.03
    },
    {
      "NAME": "uLobes",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "uMorph",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "uLayers",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 2.0,
      "MAX": 8.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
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
      "NAME": "uAudioHigh",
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
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    uv *= uScale;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float m = uLobes + sin(t) * audioKick;
    
    // Gielis formula approximation
    float a = 1.0, b = 1.0;
    float n1 = 0.3, n2 = 0.3, n3 = 0.3;
    float part1 = pow(abs(cos(m * theta / 4.0) / a), n2);
    float part2 = pow(abs(sin(m * theta / 4.0) / b), n3);
    float rad = pow(part1 + part2, -1.0 / n1) * (0.6 + audioKick * 0.2);
    
    vec3 col = vec3(0.0);
    for (int i = 1; i <= 8; i++) {
        if (float(i) > uLayers) continue;
        float ringDist = abs(r - rad * (float(i) * 0.25));
        float line = uGlow / (ringDist + 0.002);
        col += vec3(0.1, 0.6, 1.0) * line * (1.0 - float(i) * 0.1);
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
