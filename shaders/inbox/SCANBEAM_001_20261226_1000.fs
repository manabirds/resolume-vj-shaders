/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Razor-sharp robotic laser scan beams sweep out from opposite corner pivots, stretching crisp intersecting volumetric light wedges across pure pitch-black stage darkness.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 16.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = TIME * uSpeed + phase * 6.2831853;
    float ang1 = sin(t * 0.5) * uSpread;
    float ang2 = cos(t * 0.7) * uSpread;
    
    vec2 p1 = uv - vec2(-0.8, -0.8);
    vec2 p2 = uv - vec2(0.8, 0.8);
    
    float a1 = atan(p1.y, p1.x) - ang1;
    float a2 = atan(p2.y, p2.x) - ang2;
    
    float beam1 = pow(abs(sin(a1 * uBeamCount)), uSharpness);
    float beam2 = pow(abs(sin(a2 * uBeamCount)), uSharpness);
    
    float bassBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    beam1 *= (1.0 + 2.0 * bassBoost);
    
    vec3 col = vec3(0.9, 0.1, 0.5) * beam1 + vec3(0.1, 0.8, 0.95) * beam2;
    col /= (1.0 + col);
    
    float l = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, l);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
