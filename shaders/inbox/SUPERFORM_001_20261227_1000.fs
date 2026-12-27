/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A luminous Gielis Superformula emblem floats cleanly in dark space, morphing fluidly between rounded organic petals and crisp angular star polygons. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.785398, 8.0);
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float r = length(uv) * uScale;
    float theta = atan(uv.y, uv.x);
    
    float m = uMorph + 0.2 * sin(t);
    float a = 1.0, b = 1.0;
    float n1 = 0.3, n2 = 1.7, n3 = 1.7;
    float part1 = pow(abs(cos(uLobes * theta * 0.25) / a), n2);
    float part2 = pow(abs(sin(uLobes * theta * 0.25) / b), n3);
    float radiusGielis = pow(part1 + part2, -1.0 / n1);
    
    float ring = abs(r - radiusGielis * (1.0 + 0.2 * audioL));
    float pattern = smoothstep(0.04, 0.01, mod(ring * uLayers, 1.0) - 0.5);
    
    vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.2, 1.0), sin(theta + t) * 0.5 + 0.5);
    col *= pattern * uGlow;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
