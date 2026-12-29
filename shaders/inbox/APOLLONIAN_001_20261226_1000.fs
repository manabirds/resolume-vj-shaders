/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Nested tangent circles subdivide recursively through iterative Mobius circle inversion, suspending razor-thin luminous ring boundaries inside wide pitch-black negative space.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 p = uv;
    float s = 1.0;
    float minDst = 10.0;
    
    for(int i = 0; i < 7; i++) {
        p = abs(p) - (0.5 + uFoldOffset);
        float dotP = dot(p, p);
        float k = max(0.95 / max(dotP, 0.0001), 0.1);
        p *= k;
        s *= k;
        minDst = min(minDst, abs(dot(p, p) - 1.0) / s);
    }
    
    float ring = smoothstep(uGlow + audioMod * 0.01, 0.0, minDst);
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.8, 0.95) * ring * (1.5 + audioMod);
    col += vec3(0.95, 0.6, 0.2) * ring * 0.7;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
