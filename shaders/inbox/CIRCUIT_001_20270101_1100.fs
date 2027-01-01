/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical 45-degree chamfered PCB circuit traces branch out from an open black central spine, flashing synchronized clock-tick data pulses and crisp blooms across plated via junctions.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uTraceDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 }, { "NAME": "uPacketRate", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.7 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= uScale;
    vec2 st = abs(uv);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    
    vec2 grid = fract(st * uTraceDensity) - 0.5;
    float d = min(abs(grid.x), abs(grid.y));
    float line = smoothstep(0.04, 0.01, d) * uGlow;
    
    float cellId = floor(st.x * uTraceDensity) + floor(st.y * uTraceDensity);
    float packet = step(0.92, fract(cellId * 0.37 + t * uPacketRate * 0.5));
    packet *= (1.0 + shapeAudio(uAudioLow) * 3.0);
    
    vec3 col = mix(vec3(0.0, 0.7, 1.0), vec3(1.0, 0.1, 0.6), fract(cellId * 0.1));
    col *= (line + packet * 2.0);
    
    float centerMask = smoothstep(uCenterDim - 0.1, uCenterDim + 0.1, length(uv));
    col *= centerMask;
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
