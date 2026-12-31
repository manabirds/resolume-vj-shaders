/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous quarter-circle Truchet arcs weave continuous glowing circuit paths across pitch-black space while localized signal pulses race through sporadically flipping tile junctions.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 }, { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    vec2 st = uv * uScale;
    vec2 id = floor(st);
    vec2 gv = fract(st);
    
    float hash = fract(sin(dot(id, vec2(12.9898, 78.233))) * 43758.5453);
    if (hash > 0.5) gv.x = 1.0 - gv.x;
    
    float d = abs(length(gv) - 0.5);
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float arc = smoothstep(uLineWidth, 0.0, d);
    float pulse = sin(atan(gv.y, gv.x) * 4.0 - t * 3.0 + hash * 6.28) * 0.5 + 0.5;
    
    vec3 col = vec3(0.0, 0.8, 0.95) * arc * (0.8 + pulse * 1.2) * (1.0 + audioMod * 1.5);
    col += vec3(0.9, 0.2, 0.9) * smoothstep(0.02, 0.0, d) * pulse;
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(luma, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
