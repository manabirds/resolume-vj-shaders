/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A glowing phosphor vector beam traces a continuous luminous loop that smoothly interpolates between a smooth circle and a multi-pointed star.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uPoints", "TYPE": "float", "DEFAULT": 5.0, "MIN": 3.0, "MAX": 9.0 }, { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 2.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0);
    
    float targetR = 0.5 + 0.1 * sin(theta * uPoints + t * 6.2831853) * uMorph;
    float trace = smoothstep(0.02, 0.0, abs(r - targetR));
    
    if (r < uCenterGap) trace = 0.0;
    
    vec3 col = vec3(1.0, 0.7, 0.3) * trace * uGlow;
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
