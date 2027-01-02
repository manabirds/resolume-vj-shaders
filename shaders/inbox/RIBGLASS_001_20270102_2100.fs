/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Vertical fluted glass pillars refract glowing liquid light gradients into shimmering cylindrical highlights.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 }, { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audio = pow(clamp(audioMed + uAudioMid, 0.0, 1.0), 2.5);
    
    float ribCoord = fract(uv.x * uRibs) - 0.5;
    float lensNormal = sin(ribCoord * 3.14159265);
    float refractX = uv.x + lensNormal * uRefraction * (1.0 + audio);
    
    vec2 warpedUV = vec2(refractX, uv.y - t * 0.2);
    
    vec3 col = 0.5 + 0.5 * cos(6.2831853 * (uIridescence * warpedUV.y + vec3(0.0, 0.33, 0.67) + audio));
    float highlight = pow(abs(lensNormal), 4.0) * (2.0 + audio * 3.0);
    col += vec3(highlight * 0.8, highlight * 0.9, highlight);
    
    gl_FragColor = vec4(col, 1.0);
}
