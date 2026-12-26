/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Glowing Truchet tile dual-arc circuits form an intricate geometric maze with traveling light pulses traversing the pathways across a pitch-black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 }, { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec2 st = uv * uScale;
    vec2 n = floor(st);
    vec2 gv = fract(st) - 0.5;
    
    float h = fract(sin(dot(n, vec2(12.9898, 78.233))) * 43758.5453);
    if(h < 0.5) gv.x *= -1.0;
    
    float d1 = abs(length(gv - 0.5) - 0.5);
    float d2 = abs(length(gv + 0.5) - 0.5);
    float arcDist = min(d1, d2);
    
    float line = smoothstep(uLineWidth, 0.0, arcDist);
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float pulse = sin(arcDist * 20.0 - t * 4.0 + h * 6.28318) * 0.5 + 0.5;
    vec3 col = vec3(0.0, 0.7, 1.0) * line + vec3(1.0, 0.3, 0.9) * line * pulse * (1.0 + audioMod);
    col /= (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
