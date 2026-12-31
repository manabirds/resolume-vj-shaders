/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A symmetric architectural rig of high-intensity stage blinder LEDs flashes blinding white bursts and sweeping chase patterns across the frame.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uBarAngle", "Type": "float", "DEFAULT": 0.785, "MIN": 0.0, "MAX": 1.57 }, { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.45 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { float lum = dot(col, vec3(0.2126, 0.7152, 0.0722)); return smoothstep(floorLow, floorHigh, lum); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y) * uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float cellId = floor(p.y * uDotDensity);
    float cellHash = fract(sin(cellId * 127.1) * 43758.5453);
    float flash = step(1.0 - uStrobeDuty, fract(t * 2.0 + cellHash));
    float barLine = smoothstep(0.08, 0.0, abs(p.x - 0.6));
    vec3 col = vec3(0.9, 0.95, 1.0) * barLine * flash * uGlow;
    col += vec3(0.2, 0.7, 1.0) * barLine * 0.4;
    col = col / (1.0 + col);
    col = acesApprox(col);
    float alpha = layer3Alpha(col, 0.02, 0.08) * uAlphaMode;
    gl_FragColor = vec4(col, alpha);
}
