/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An Apollonian gasket fractal nests smaller and smaller glowing tangent circles within one another, producing an intricate recursive web of neon rims.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = TIME * uSpeed + phase * 6.2831853;
    float aLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv;
    float s = 1.0;
    
    for (int i = 0; i < 7; i++) {
        p = abs(p) - (0.3 + uFoldOffset * sin(t * 0.2));
        float dotP = dot(p, p);
        float scaleFactor = max(dotP, 0.0001);
        p = p / scaleFactor;
        s *= scaleFactor;
    }
    
    float d = (length(p) - 1.0) / s;
    float glow = uGlow * (1.0 + aLow * 2.0) / (abs(d) + 0.002);
    
    vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.8, 0.2), sin(t + length(uv)) * 0.5 + 0.5);
    col *= glow;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (1.0 + col);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
