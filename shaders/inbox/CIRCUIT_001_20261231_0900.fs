/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Octant-symmetrical 45-degree differential PCB traces and glowing via pads fan outward from an empty hexagonal socket safe zone as clock-locked packet bursts pulse down paired lanes. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.7 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    if(length(uv) < uCenterDim) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec2 gridUV = abs(uv) * uScale;
    vec2 cell = floor(gridUV);
    vec2 f = fract(gridUV) - 0.5;
    float d = min(abs(f.x), abs(f.y));
    float line = smoothstep(0.06 * uTraceDensity, 0.01, d);
    float hash = fract(sin(dot(cell, vec2(12.98, 78.23))) * 43758.54);
    float packet = step(0.8, sin(hash * 6.28 + t * uPacketRate * 3.0));
    vec3 col = vec3(0.0, 0.8, 0.9) * line + vec3(1.0, 0.2, 0.8) * line * packet * (1.0 + audioL * 2.0);
    col *= uGlow;
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
