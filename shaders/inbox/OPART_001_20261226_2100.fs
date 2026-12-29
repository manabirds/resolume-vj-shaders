/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-contrast black-and-white geometric stripes warp across a virtual spherical lens, creating a hypnotic illusion of depth and motion across the viewport.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uBulge", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uArcFreq", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uCenterDim", "TYPE": "bool", "DEFAULT": false }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float loopProgress = mod(TIME * uSpeed * 0.1, 1.0);
    float t = loopProgress * 6.2831853;
    float audioBump = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float bulgeFactor = 1.0 + uBulge * (1.0 - r * 1.5) + audioBump;
    vec2 warpedUv = uv * bulgeFactor * uScale;
    
    float pattern = sin(length(warpedUv) * uArcFreq - t);
    float line = smoothstep(0.4, 0.6, abs(pattern));
    
    vec3 iceWhite = vec3(0.9, 0.95, 1.0);
    vec3 electricCyan = vec3(0.0, 0.8, 1.0);
    
    vec3 col = mix(electricCyan, iceWhite, line) * uGlow;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
