/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "An intricate symmetrical PCB circuit trace network maps out angular pathways across a pitch-black plane while glowing data pulses race through copper-colored tracks. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
precision mediump float;
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 p = abs(uv) * uScale;
    vec2 fp = fract(p);
    float trace = min(abs(fp.x - 0.5), abs(fp.y - 0.5));
    float line = smoothstep(0.08, 0.02, trace);
    float pulse = fract(dot(floor(p), vec2(1.0)) * 0.1 + t * uPacketRate);
    float spark = smoothstep(0.85, 1.0, sin(pulse * 6.2831853));
    spark *= (1.0 + 2.5 * pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
    vec3 col = mix(vec3(0.0, 1.0, 0.8), vec3(1.0, 0.2, 0.8), spark) * line * uGlow;
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * alpha, alpha);
}
