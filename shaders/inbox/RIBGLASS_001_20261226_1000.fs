/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 }, { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 }, { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ], "DESCRIPTION": "Edge-to-edge vertical cylindrical glass ribs refract rising iridescent liquid light ribbons with razor-sharp specular seam edges and chromatic edge dispersion." }*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float ribCoord = uv.x * uRibs;
    float ribFract = fract(ribCoord);
    float ribNormal = sin(ribFract * 6.2831853);
    
    float flow = uv.y * 3.0 - t * 2.0 + ribNormal * uRefraction;
    float audioVal = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float wave = sin(flow + tCircle.x * 2.0) * 0.5 + 0.5;
    wave += audioVal * 0.5;
    
    vec3 col = vec3(
        sin(wave * 3.1415 + 0.0 * uIridescence),
        sin(wave * 3.1415 + 2.094 * uIridescence),
        sin(wave * 3.1415 + 4.188 * uIridescence)
    ) * 0.5 + 0.5;
    
    float specular = pow(abs(ribNormal), 8.0) * (1.0 + wave);
    col += vec3(specular);
    
    col *= (0.4 + 0.6 * uv.y);
    gl_FragColor = vec4(col, 1.0);
}
