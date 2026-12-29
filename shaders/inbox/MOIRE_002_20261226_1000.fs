/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A softly masked circular aperture reveals razor-sharp Moire beat patterns as expanding concentric wave rings collide with a counter-shearing parallel laser line grating over pitch black. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed;
    float kick = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float ang = atan(uv.y, uv.x) + t * 0.2;
    
    float ringP = sin(r * uDensity - t * 2.0);
    float gridP = sin((uv.x * cos(ang) - uv.y * sin(ang)) * uDensity * 0.8 + kick);
    
    float moire = abs(ringP * gridP);
    float laser = exp(-moire * uSharpness);
    
    vec3 col = vec3(0.1, 0.9, 1.0) * laser;
    col = (1.0 - exp(-col * 1.3));
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
