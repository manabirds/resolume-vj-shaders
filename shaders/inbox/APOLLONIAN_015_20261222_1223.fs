/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Apollonian Circle Inversion Rig",
  "TYPE": "generator",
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
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCirc = vec2(cos(t), sin(t));
    
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec2 p = uv * (uScale + kick * 0.3);
    
    float s = 1.0;
    for (int i = 0; i < 7; i++) {
        p = abs(p - floor(p + 0.5 + uFoldOffset * 0.1)) - 0.25;
        float d = dot(p, p);
        float k = 1.0 / max(d, 0.001);
        p *= k;
        s *= k;
        p += tCirc * 0.05;
    }
    
    float dist = (length(p) - 0.3) / s;
    float ringGlow = uGlow / (abs(dist) + uGlow * 0.5);
    
    vec3 col = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.7, 0.1), clamp(s * 0.02, 0.0, 1.0));
    col *= ringGlow;
    col += vec3(1.0) * pow(ringGlow, 3.0) * 0.5;
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
