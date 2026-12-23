/*{ "ISFVSN": "2.0", "TYPE": "AUTOMATIC", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Celestial astrolabe compass with tilted orbital rings.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    float ring1 = abs(r - 0.5);
    col += vec3(1.0, 0.8, 0.2) * (0.003 / (ring1 + 0.001)) * (1.0 + audioBoost);
    
    float ticks = step(0.9, cos(theta * uTicks));
    float tickRing = abs(r - 0.55);
    col += vec3(0.0, 0.9, 1.0) * (0.002 / (tickRing + 0.001)) * ticks;
    
    float rotTheta = theta + t;
    float orbitY = uv.y / (1.0 + uTilt);
    float orbitR = length(vec2(uv.x, orbitY));
    float orbitDist = abs(orbitR - 0.35);
    col += vec3(0.7, 0.2, 1.0) * (0.004 / (orbitDist + 0.001));
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
