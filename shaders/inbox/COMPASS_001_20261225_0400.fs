/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Celestial astrolabe compass with tilted orbital rings on a pure pitch-black background with wide negative space.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float loopProgress = mod(TIME * uSpeed * 0.1, 1.0);
    float t = loopProgress * 6.2831853;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    vec3 col = vec3(0.0);
    
    float ringD = abs(r - 0.5) - 0.005;
    float ringMask = 1.0 - smoothstep(0.0, 0.01, abs(ringD));
    
    float tickAngle = abs(mod(theta + t, 6.2831853 / uTicks) - 3.14159 / uTicks);
    float tickMask = step(0.85, tickAngle / (3.14159 / uTicks)) * step(0.45, r) * step(r, 0.55);
    
    float audioBoost = 1.0 + shapeAudio(uAudioMid) * 2.0;
    
    col += vec3(1.0, 0.8, 0.2) * (ringMask + tickMask) * audioBoost;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
