/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Luminous comet trails streak radially outward at warp speed across pitch-black space while leaving a clean circular central safe zone completely unobstructed. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 }, { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.785398, 8.0);
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float cellId = floor(theta * uDensity * 4.0);
    float cellHash = fract(sin(cellId * 78.233) * 43758.5453);
    
    float speedFactor = (2.0 + cellHash * 3.0) * (1.0 + 2.0 * audioL);
    float distAnim = fract(cellHash * 10.0 + t * speedFactor * 0.2);
    
    float trail = smoothstep(uTrailLength, 0.0, abs(r - distAnim * 1.5));
    vec3 col = mix(vec3(0.0, 0.6, 1.0), vec3(0.9, 0.95, 1.0), cellHash) * trail;
    
    col *= smoothstep(uSpread, uSpread + 0.1, r);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
